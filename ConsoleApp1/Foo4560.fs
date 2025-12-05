namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4560 =
    | Foo of Foo4559
    | Bar

[<RequireQualifiedAccess>]
module Foo4560 =
    let foo: Foo4560 = Foo4560.Foo Foo4559.foo

    let tryGetFoo (foo: Foo4560) : Foo4559 option =
        match foo with
        | Foo4560.Foo foo -> Some foo
        | Foo4560.Bar -> None
