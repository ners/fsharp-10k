namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo814 =
    | Foo of Foo813
    | Bar

[<RequireQualifiedAccess>]
module Foo814 =
    let foo: Foo814 = Foo814.Foo Foo813.foo

    let tryGetFoo (foo: Foo814) : Foo813 option =
        match foo with
        | Foo814.Foo foo -> Some foo
        | Foo814.Bar -> None
