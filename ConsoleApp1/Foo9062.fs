namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9062 =
    | Foo of Foo9061
    | Bar

[<RequireQualifiedAccess>]
module Foo9062 =
    let foo: Foo9062 = Foo9062.Foo Foo9061.foo

    let tryGetFoo (foo: Foo9062) : Foo9061 option =
        match foo with
        | Foo9062.Foo foo -> Some foo
        | Foo9062.Bar -> None
