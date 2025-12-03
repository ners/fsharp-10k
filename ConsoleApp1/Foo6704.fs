namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6704 = Foo of Foo6703 | Bar

[<RequireQualifiedAccess>]
module Foo6704 =
    let foo: Foo6704 = Foo6704.Foo Foo6703.foo
