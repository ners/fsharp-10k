namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8859 = Foo of Foo8858 | Bar

[<RequireQualifiedAccess>]
module Foo8859 =
    let foo: Foo8859 = Foo8859.Foo Foo8858.foo
