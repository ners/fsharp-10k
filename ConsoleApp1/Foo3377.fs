namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3377 =
    | Foo of Foo3376
    | Bar

[<RequireQualifiedAccess>]
module Foo3377 =
    let foo: Foo3377 = Foo3377.Foo Foo3376.foo

    let tryGetFoo (foo: Foo3377) : Foo3376 option =
        match foo with
        | Foo3377.Foo foo -> Some foo
        | Foo3377.Bar -> None
