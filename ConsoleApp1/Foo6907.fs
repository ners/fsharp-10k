namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6907 = Foo of Foo6906 | Bar

[<RequireQualifiedAccess>]
module Foo6907 =
    let foo: Foo6907 = Foo6907.Foo Foo6906.foo
