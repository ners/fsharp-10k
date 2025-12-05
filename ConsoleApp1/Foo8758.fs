namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8758 =
    | Foo of Foo8757
    | Bar

[<RequireQualifiedAccess>]
module Foo8758 =
    let foo: Foo8758 = Foo8758.Foo Foo8757.foo

    let tryGetFoo (foo: Foo8758) : Foo8757 option =
        match foo with
        | Foo8758.Foo foo -> Some foo
        | Foo8758.Bar -> None
