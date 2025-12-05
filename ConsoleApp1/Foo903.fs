namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo903 =
    | Foo of Foo902
    | Bar

[<RequireQualifiedAccess>]
module Foo903 =
    let foo: Foo903 = Foo903.Foo Foo902.foo

    let tryGetFoo (foo: Foo903) : Foo902 option =
        match foo with
        | Foo903.Foo foo -> Some foo
        | Foo903.Bar -> None
