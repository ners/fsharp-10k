namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2037 =
    | Foo of Foo2036
    | Bar

[<RequireQualifiedAccess>]
module Foo2037 =
    let foo: Foo2037 = Foo2037.Foo Foo2036.foo

    let tryGetFoo (foo: Foo2037) : Foo2036 option =
        match foo with
        | Foo2037.Foo foo -> Some foo
        | Foo2037.Bar -> None
