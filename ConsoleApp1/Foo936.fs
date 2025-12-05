namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo936 =
    | Foo of Foo935
    | Bar

[<RequireQualifiedAccess>]
module Foo936 =
    let foo: Foo936 = Foo936.Foo Foo935.foo

    let tryGetFoo (foo: Foo936) : Foo935 option =
        match foo with
        | Foo936.Foo foo -> Some foo
        | Foo936.Bar -> None
