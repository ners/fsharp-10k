namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9293 =
    | Foo of Foo9292
    | Bar

[<RequireQualifiedAccess>]
module Foo9293 =
    let foo: Foo9293 = Foo9293.Foo Foo9292.foo

    let tryGetFoo (foo: Foo9293) : Foo9292 option =
        match foo with
        | Foo9293.Foo foo -> Some foo
        | Foo9293.Bar -> None
