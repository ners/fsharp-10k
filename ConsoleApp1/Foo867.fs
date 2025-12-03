namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo867 = Foo of Foo866 | Bar

[<RequireQualifiedAccess>]
module Foo867 =
    let foo: Foo867 = Foo867.Foo Foo866.foo
