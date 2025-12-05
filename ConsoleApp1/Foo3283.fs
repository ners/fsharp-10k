namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3283 =
    | Foo of Foo3282
    | Bar

[<RequireQualifiedAccess>]
module Foo3283 =
    let foo: Foo3283 = Foo3283.Foo Foo3282.foo

    let tryGetFoo (foo: Foo3283) : Foo3282 option =
        match foo with
        | Foo3283.Foo foo -> Some foo
        | Foo3283.Bar -> None
