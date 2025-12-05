namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4018 =
    | Foo of Foo4017
    | Bar

[<RequireQualifiedAccess>]
module Foo4018 =
    let foo: Foo4018 = Foo4018.Foo Foo4017.foo

    let tryGetFoo (foo: Foo4018) : Foo4017 option =
        match foo with
        | Foo4018.Foo foo -> Some foo
        | Foo4018.Bar -> None
