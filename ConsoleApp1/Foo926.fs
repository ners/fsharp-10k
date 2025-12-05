namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo926 =
    | Foo of Foo925
    | Bar

[<RequireQualifiedAccess>]
module Foo926 =
    let foo: Foo926 = Foo926.Foo Foo925.foo

    let tryGetFoo (foo: Foo926) : Foo925 option =
        match foo with
        | Foo926.Foo foo -> Some foo
        | Foo926.Bar -> None
