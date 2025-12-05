namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo615 =
    | Foo of Foo614
    | Bar

[<RequireQualifiedAccess>]
module Foo615 =
    let foo: Foo615 = Foo615.Foo Foo614.foo

    let tryGetFoo (foo: Foo615) : Foo614 option =
        match foo with
        | Foo615.Foo foo -> Some foo
        | Foo615.Bar -> None
