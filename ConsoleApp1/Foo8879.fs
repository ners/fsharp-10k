namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8879 = Foo of Foo8878 | Bar

[<RequireQualifiedAccess>]
module Foo8879 =
    let foo: Foo8879 = Foo8879.Foo Foo8878.foo
