namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1037 =
    | Foo of Foo1036
    | Bar

[<RequireQualifiedAccess>]
module Foo1037 =
    let foo: Foo1037 = Foo1037.Foo Foo1036.foo

    let tryGetFoo (foo: Foo1037) : Foo1036 option =
        match foo with
        | Foo1037.Foo foo -> Some foo
        | Foo1037.Bar -> None
