namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9912 =
    | Foo of Foo9911
    | Bar

[<RequireQualifiedAccess>]
module Foo9912 =
    let foo: Foo9912 = Foo9912.Foo Foo9911.foo

    let tryGetFoo (foo: Foo9912) : Foo9911 option =
        match foo with
        | Foo9912.Foo foo -> Some foo
        | Foo9912.Bar -> None
