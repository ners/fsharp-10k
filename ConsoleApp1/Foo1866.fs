namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1866 =
    | Foo of Foo1865
    | Bar

[<RequireQualifiedAccess>]
module Foo1866 =
    let foo: Foo1866 = Foo1866.Foo Foo1865.foo

    let tryGetFoo (foo: Foo1866) : Foo1865 option =
        match foo with
        | Foo1866.Foo foo -> Some foo
        | Foo1866.Bar -> None
