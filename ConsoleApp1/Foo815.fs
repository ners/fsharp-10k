namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo815 =
    | Foo of Foo814
    | Bar

[<RequireQualifiedAccess>]
module Foo815 =
    let foo: Foo815 = Foo815.Foo Foo814.foo

    let tryGetFoo (foo: Foo815) : Foo814 option =
        match foo with
        | Foo815.Foo foo -> Some foo
        | Foo815.Bar -> None
