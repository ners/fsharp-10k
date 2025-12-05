namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9911 =
    | Foo of Foo9910
    | Bar

[<RequireQualifiedAccess>]
module Foo9911 =
    let foo: Foo9911 = Foo9911.Foo Foo9910.foo

    let tryGetFoo (foo: Foo9911) : Foo9910 option =
        match foo with
        | Foo9911.Foo foo -> Some foo
        | Foo9911.Bar -> None
