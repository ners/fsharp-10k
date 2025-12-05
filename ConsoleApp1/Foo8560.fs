namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8560 =
    | Foo of Foo8559
    | Bar

[<RequireQualifiedAccess>]
module Foo8560 =
    let foo: Foo8560 = Foo8560.Foo Foo8559.foo

    let tryGetFoo (foo: Foo8560) : Foo8559 option =
        match foo with
        | Foo8560.Foo foo -> Some foo
        | Foo8560.Bar -> None
