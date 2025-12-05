namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8672 =
    | Foo of Foo8671
    | Bar

[<RequireQualifiedAccess>]
module Foo8672 =
    let foo: Foo8672 = Foo8672.Foo Foo8671.foo

    let tryGetFoo (foo: Foo8672) : Foo8671 option =
        match foo with
        | Foo8672.Foo foo -> Some foo
        | Foo8672.Bar -> None
