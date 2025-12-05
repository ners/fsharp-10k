namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4857 =
    | Foo of Foo4856
    | Bar

[<RequireQualifiedAccess>]
module Foo4857 =
    let foo: Foo4857 = Foo4857.Foo Foo4856.foo

    let tryGetFoo (foo: Foo4857) : Foo4856 option =
        match foo with
        | Foo4857.Foo foo -> Some foo
        | Foo4857.Bar -> None
