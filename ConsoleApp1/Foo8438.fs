namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8438 =
    | Foo of Foo8437
    | Bar

[<RequireQualifiedAccess>]
module Foo8438 =
    let foo: Foo8438 = Foo8438.Foo Foo8437.foo

    let tryGetFoo (foo: Foo8438) : Foo8437 option =
        match foo with
        | Foo8438.Foo foo -> Some foo
        | Foo8438.Bar -> None
