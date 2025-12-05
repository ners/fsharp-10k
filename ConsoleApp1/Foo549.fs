namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo549 =
    | Foo of Foo548
    | Bar

[<RequireQualifiedAccess>]
module Foo549 =
    let foo: Foo549 = Foo549.Foo Foo548.foo

    let tryGetFoo (foo: Foo549) : Foo548 option =
        match foo with
        | Foo549.Foo foo -> Some foo
        | Foo549.Bar -> None
