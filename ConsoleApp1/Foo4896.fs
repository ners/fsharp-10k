namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4896 =
    | Foo of Foo4895
    | Bar

[<RequireQualifiedAccess>]
module Foo4896 =
    let foo: Foo4896 = Foo4896.Foo Foo4895.foo

    let tryGetFoo (foo: Foo4896) : Foo4895 option =
        match foo with
        | Foo4896.Foo foo -> Some foo
        | Foo4896.Bar -> None
