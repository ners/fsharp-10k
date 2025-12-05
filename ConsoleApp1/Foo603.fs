namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo603 =
    | Foo of Foo602
    | Bar

[<RequireQualifiedAccess>]
module Foo603 =
    let foo: Foo603 = Foo603.Foo Foo602.foo

    let tryGetFoo (foo: Foo603) : Foo602 option =
        match foo with
        | Foo603.Foo foo -> Some foo
        | Foo603.Bar -> None
