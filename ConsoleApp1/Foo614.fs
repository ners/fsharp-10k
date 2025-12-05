namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo614 =
    | Foo of Foo613
    | Bar

[<RequireQualifiedAccess>]
module Foo614 =
    let foo: Foo614 = Foo614.Foo Foo613.foo

    let tryGetFoo (foo: Foo614) : Foo613 option =
        match foo with
        | Foo614.Foo foo -> Some foo
        | Foo614.Bar -> None
