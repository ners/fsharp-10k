namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo259 =
    | Foo of Foo258
    | Bar

[<RequireQualifiedAccess>]
module Foo259 =
    let foo: Foo259 = Foo259.Foo Foo258.foo

    let tryGetFoo (foo: Foo259) : Foo258 option =
        match foo with
        | Foo259.Foo foo -> Some foo
        | Foo259.Bar -> None
