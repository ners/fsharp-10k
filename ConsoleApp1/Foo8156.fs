namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8156 =
    | Foo of Foo8155
    | Bar

[<RequireQualifiedAccess>]
module Foo8156 =
    let foo: Foo8156 = Foo8156.Foo Foo8155.foo

    let tryGetFoo (foo: Foo8156) : Foo8155 option =
        match foo with
        | Foo8156.Foo foo -> Some foo
        | Foo8156.Bar -> None
