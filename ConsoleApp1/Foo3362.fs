namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3362 =
    | Foo of Foo3361
    | Bar

[<RequireQualifiedAccess>]
module Foo3362 =
    let foo: Foo3362 = Foo3362.Foo Foo3361.foo

    let tryGetFoo (foo: Foo3362) : Foo3361 option =
        match foo with
        | Foo3362.Foo foo -> Some foo
        | Foo3362.Bar -> None
