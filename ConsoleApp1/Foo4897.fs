namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4897 =
    | Foo of Foo4896
    | Bar

[<RequireQualifiedAccess>]
module Foo4897 =
    let foo: Foo4897 = Foo4897.Foo Foo4896.foo

    let tryGetFoo (foo: Foo4897) : Foo4896 option =
        match foo with
        | Foo4897.Foo foo -> Some foo
        | Foo4897.Bar -> None
