namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5672 =
    | Foo of Foo5671
    | Bar

[<RequireQualifiedAccess>]
module Foo5672 =
    let foo: Foo5672 = Foo5672.Foo Foo5671.foo

    let tryGetFoo (foo: Foo5672) : Foo5671 option =
        match foo with
        | Foo5672.Foo foo -> Some foo
        | Foo5672.Bar -> None
