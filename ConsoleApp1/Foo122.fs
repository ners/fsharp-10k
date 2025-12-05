namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo122 =
    | Foo of Foo121
    | Bar

[<RequireQualifiedAccess>]
module Foo122 =
    let foo: Foo122 = Foo122.Foo Foo121.foo

    let tryGetFoo (foo: Foo122) : Foo121 option =
        match foo with
        | Foo122.Foo foo -> Some foo
        | Foo122.Bar -> None
