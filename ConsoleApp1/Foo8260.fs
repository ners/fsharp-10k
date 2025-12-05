namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8260 =
    | Foo of Foo8259
    | Bar

[<RequireQualifiedAccess>]
module Foo8260 =
    let foo: Foo8260 = Foo8260.Foo Foo8259.foo

    let tryGetFoo (foo: Foo8260) : Foo8259 option =
        match foo with
        | Foo8260.Foo foo -> Some foo
        | Foo8260.Bar -> None
