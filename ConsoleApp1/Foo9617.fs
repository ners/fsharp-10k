namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9617 =
    | Foo of Foo9616
    | Bar

[<RequireQualifiedAccess>]
module Foo9617 =
    let foo: Foo9617 = Foo9617.Foo Foo9616.foo

    let tryGetFoo (foo: Foo9617) : Foo9616 option =
        match foo with
        | Foo9617.Foo foo -> Some foo
        | Foo9617.Bar -> None
