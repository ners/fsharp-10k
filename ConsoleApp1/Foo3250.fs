namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3250 =
    | Foo of Foo3249
    | Bar

[<RequireQualifiedAccess>]
module Foo3250 =
    let foo: Foo3250 = Foo3250.Foo Foo3249.foo

    let tryGetFoo (foo: Foo3250) : Foo3249 option =
        match foo with
        | Foo3250.Foo foo -> Some foo
        | Foo3250.Bar -> None
