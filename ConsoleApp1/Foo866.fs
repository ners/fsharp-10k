namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo866 =
    | Foo of Foo865
    | Bar

[<RequireQualifiedAccess>]
module Foo866 =
    let foo: Foo866 = Foo866.Foo Foo865.foo

    let tryGetFoo (foo: Foo866) : Foo865 option =
        match foo with
        | Foo866.Foo foo -> Some foo
        | Foo866.Bar -> None
