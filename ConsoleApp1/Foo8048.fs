namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8048 =
    | Foo of Foo8047
    | Bar

[<RequireQualifiedAccess>]
module Foo8048 =
    let foo: Foo8048 = Foo8048.Foo Foo8047.foo

    let tryGetFoo (foo: Foo8048) : Foo8047 option =
        match foo with
        | Foo8048.Foo foo -> Some foo
        | Foo8048.Bar -> None
