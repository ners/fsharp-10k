namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8929 = Foo of Foo8928 | Bar

[<RequireQualifiedAccess>]
module Foo8929 =
    let foo: Foo8929 = Foo8929.Foo Foo8928.foo
