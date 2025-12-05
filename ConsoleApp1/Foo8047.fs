namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8047 =
    | Foo of Foo8046
    | Bar

[<RequireQualifiedAccess>]
module Foo8047 =
    let foo: Foo8047 = Foo8047.Foo Foo8046.foo

    let tryGetFoo (foo: Foo8047) : Foo8046 option =
        match foo with
        | Foo8047.Foo foo -> Some foo
        | Foo8047.Bar -> None
