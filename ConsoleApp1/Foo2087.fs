namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2087 =
    | Foo of Foo2086
    | Bar

[<RequireQualifiedAccess>]
module Foo2087 =
    let foo: Foo2087 = Foo2087.Foo Foo2086.foo

    let tryGetFoo (foo: Foo2087) : Foo2086 option =
        match foo with
        | Foo2087.Foo foo -> Some foo
        | Foo2087.Bar -> None
