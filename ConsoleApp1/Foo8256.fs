namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8256 =
    | Foo of Foo8255
    | Bar

[<RequireQualifiedAccess>]
module Foo8256 =
    let foo: Foo8256 = Foo8256.Foo Foo8255.foo

    let tryGetFoo (foo: Foo8256) : Foo8255 option =
        match foo with
        | Foo8256.Foo foo -> Some foo
        | Foo8256.Bar -> None
