namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2693 =
    | Foo of Foo2692
    | Bar

[<RequireQualifiedAccess>]
module Foo2693 =
    let foo: Foo2693 = Foo2693.Foo Foo2692.foo

    let tryGetFoo (foo: Foo2693) : Foo2692 option =
        match foo with
        | Foo2693.Foo foo -> Some foo
        | Foo2693.Bar -> None
