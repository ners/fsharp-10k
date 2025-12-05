namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8480 =
    | Foo of Foo8479
    | Bar

[<RequireQualifiedAccess>]
module Foo8480 =
    let foo: Foo8480 = Foo8480.Foo Foo8479.foo

    let tryGetFoo (foo: Foo8480) : Foo8479 option =
        match foo with
        | Foo8480.Foo foo -> Some foo
        | Foo8480.Bar -> None
