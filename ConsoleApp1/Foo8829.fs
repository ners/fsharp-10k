namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8829 = Foo of Foo8828 | Bar

[<RequireQualifiedAccess>]
module Foo8829 =
    let foo: Foo8829 = Foo8829.Foo Foo8828.foo
