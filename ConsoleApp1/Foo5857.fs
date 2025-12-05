namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5857 =
    | Foo of Foo5856
    | Bar

[<RequireQualifiedAccess>]
module Foo5857 =
    let foo: Foo5857 = Foo5857.Foo Foo5856.foo

    let tryGetFoo (foo: Foo5857) : Foo5856 option =
        match foo with
        | Foo5857.Foo foo -> Some foo
        | Foo5857.Bar -> None
