namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8481 =
    | Foo of Foo8480
    | Bar

[<RequireQualifiedAccess>]
module Foo8481 =
    let foo: Foo8481 = Foo8481.Foo Foo8480.foo

    let tryGetFoo (foo: Foo8481) : Foo8480 option =
        match foo with
        | Foo8481.Foo foo -> Some foo
        | Foo8481.Bar -> None
