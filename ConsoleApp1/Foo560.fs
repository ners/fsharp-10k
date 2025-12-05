namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo560 =
    | Foo of Foo559
    | Bar

[<RequireQualifiedAccess>]
module Foo560 =
    let foo: Foo560 = Foo560.Foo Foo559.foo

    let tryGetFoo (foo: Foo560) : Foo559 option =
        match foo with
        | Foo560.Foo foo -> Some foo
        | Foo560.Bar -> None
