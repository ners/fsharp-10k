namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3268 =
    | Foo of Foo3267
    | Bar

[<RequireQualifiedAccess>]
module Foo3268 =
    let foo: Foo3268 = Foo3268.Foo Foo3267.foo

    let tryGetFoo (foo: Foo3268) : Foo3267 option =
        match foo with
        | Foo3268.Foo foo -> Some foo
        | Foo3268.Bar -> None
