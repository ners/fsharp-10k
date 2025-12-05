namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1936 =
    | Foo of Foo1935
    | Bar

[<RequireQualifiedAccess>]
module Foo1936 =
    let foo: Foo1936 = Foo1936.Foo Foo1935.foo

    let tryGetFoo (foo: Foo1936) : Foo1935 option =
        match foo with
        | Foo1936.Foo foo -> Some foo
        | Foo1936.Bar -> None
