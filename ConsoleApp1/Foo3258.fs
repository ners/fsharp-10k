namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3258 =
    | Foo of Foo3257
    | Bar

[<RequireQualifiedAccess>]
module Foo3258 =
    let foo: Foo3258 = Foo3258.Foo Foo3257.foo

    let tryGetFoo (foo: Foo3258) : Foo3257 option =
        match foo with
        | Foo3258.Foo foo -> Some foo
        | Foo3258.Bar -> None
