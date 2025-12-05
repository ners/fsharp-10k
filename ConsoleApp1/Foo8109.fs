namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8109 =
    | Foo of Foo8108
    | Bar

[<RequireQualifiedAccess>]
module Foo8109 =
    let foo: Foo8109 = Foo8109.Foo Foo8108.foo

    let tryGetFoo (foo: Foo8109) : Foo8108 option =
        match foo with
        | Foo8109.Foo foo -> Some foo
        | Foo8109.Bar -> None
