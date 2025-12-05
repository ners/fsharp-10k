namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6615 =
    | Foo of Foo6614
    | Bar

[<RequireQualifiedAccess>]
module Foo6615 =
    let foo: Foo6615 = Foo6615.Foo Foo6614.foo

    let tryGetFoo (foo: Foo6615) : Foo6614 option =
        match foo with
        | Foo6615.Foo foo -> Some foo
        | Foo6615.Bar -> None
