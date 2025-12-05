namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8087 =
    | Foo of Foo8086
    | Bar

[<RequireQualifiedAccess>]
module Foo8087 =
    let foo: Foo8087 = Foo8087.Foo Foo8086.foo

    let tryGetFoo (foo: Foo8087) : Foo8086 option =
        match foo with
        | Foo8087.Foo foo -> Some foo
        | Foo8087.Bar -> None
