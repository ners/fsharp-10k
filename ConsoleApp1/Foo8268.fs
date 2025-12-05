namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8268 =
    | Foo of Foo8267
    | Bar

[<RequireQualifiedAccess>]
module Foo8268 =
    let foo: Foo8268 = Foo8268.Foo Foo8267.foo

    let tryGetFoo (foo: Foo8268) : Foo8267 option =
        match foo with
        | Foo8268.Foo foo -> Some foo
        | Foo8268.Bar -> None
