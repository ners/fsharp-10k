namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8157 =
    | Foo of Foo8156
    | Bar

[<RequireQualifiedAccess>]
module Foo8157 =
    let foo: Foo8157 = Foo8157.Foo Foo8156.foo

    let tryGetFoo (foo: Foo8157) : Foo8156 option =
        match foo with
        | Foo8157.Foo foo -> Some foo
        | Foo8157.Bar -> None
