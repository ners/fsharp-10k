namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3249 =
    | Foo of Foo3248
    | Bar

[<RequireQualifiedAccess>]
module Foo3249 =
    let foo: Foo3249 = Foo3249.Foo Foo3248.foo

    let tryGetFoo (foo: Foo3249) : Foo3248 option =
        match foo with
        | Foo3249.Foo foo -> Some foo
        | Foo3249.Bar -> None
