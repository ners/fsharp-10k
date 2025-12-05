namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9875 =
    | Foo of Foo9874
    | Bar

[<RequireQualifiedAccess>]
module Foo9875 =
    let foo: Foo9875 = Foo9875.Foo Foo9874.foo

    let tryGetFoo (foo: Foo9875) : Foo9874 option =
        match foo with
        | Foo9875.Foo foo -> Some foo
        | Foo9875.Bar -> None
