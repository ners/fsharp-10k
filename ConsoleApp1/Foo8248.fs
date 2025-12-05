namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8248 =
    | Foo of Foo8247
    | Bar

[<RequireQualifiedAccess>]
module Foo8248 =
    let foo: Foo8248 = Foo8248.Foo Foo8247.foo

    let tryGetFoo (foo: Foo8248) : Foo8247 option =
        match foo with
        | Foo8248.Foo foo -> Some foo
        | Foo8248.Bar -> None
